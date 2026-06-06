import re

def analyze_scene(filename):
    with open(filename, 'r', encoding='utf-8') as f:
        content = f.read()

    # Split content by GameObject definition
    game_objects = re.split(r'--- !u!1 &', content)
    
    backgrounds = []
    
    for obj_block in game_objects[1:]:
        lines = obj_block.split('\n')
        obj_id = lines[0].split()[0]
        
        name = ""
        father_id = ""
        sprite_id = ""
        position = (0, 0, 0)
        scale = (1, 1, 1)
        active = True
        
        # Get name and components
        for line in lines:
            if "m_Name:" in line:
                name = line.split("m_Name:")[1].strip()
            if "m_IsActive:" in line:
                active = int(line.split("m_IsActive:")[1].strip()) == 1
                
        if "background" in name.lower():
            # Find the transform component associated with this game object
            # Let's search the file for transform matching this gameobject reference
            # Or we can just read the transform block following it
            backgrounds.append({
                "id": obj_id,
                "name": name,
                "active": active
            })

    # Now find positions of these backgrounds in the file
    for bg in backgrounds:
        # Search the file for Transform referencing this game object
        # Transform block looks like:
        # Transform:
        # ...
        #   m_GameObject: {fileID: bg_id}
        pattern = r'Transform:\s+m_ObjectHideFlags: \d+\s+m_CorrespondingSourceObject:.*?\s+m_PrefabInstance:.*?\s+m_PrefabAsset:.*?\s+m_GameObject: \{fileID: ' + bg["id"] + r'\}\s+serializedVersion: 2\s+m_LocalRotation:.*?\s+m_LocalPosition: \{x: ([^,]+), y: ([^,]+), z: ([^}]+)\}\s+m_LocalScale: \{x: ([^,]+), y: ([^,]+), z: ([^\}]+)\}'
        match = re.search(pattern, content, re.DOTALL)
        if match:
            bg["pos"] = (float(match.group(1)), float(match.group(2)), float(match.group(3)))
            bg["scale"] = (float(match.group(4)), float(match.group(5)), float(match.group(6)))
        else:
            bg["pos"] = "unknown"
            bg["scale"] = "unknown"
            
        # Find SpriteRenderer sprite for this game object
        pattern_sr = r'SpriteRenderer:\s+.*?\s+m_GameObject: \{fileID: ' + bg["id"] + r'\}.*?\s+m_Sprite: \{fileID: ([^,]+), guid: ([^,]+), type: \d+\}'
        match_sr = re.search(pattern_sr, content, re.DOTALL)
        if match_sr:
            bg["sprite_guid"] = match_sr.group(2)
        else:
            bg["sprite_guid"] = "unknown"

    for bg in backgrounds:
        print(f"Name: {bg['name']} | Active: {bg['active']} | Pos: {bg['pos']} | Scale: {bg['scale']} | Sprite GUID: {bg['sprite_guid']}")

if __name__ == '__main__':
    analyze_scene('Assets/Scenes/SampleScene.unity')
