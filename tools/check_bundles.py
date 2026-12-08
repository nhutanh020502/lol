import json, os
with open('tools/heroes_audit.json', 'r', encoding='utf-8') as f:
    heroes = json.load(f)['heroes']
tex_files = {f.lower() for f in os.listdir('apk_extracted/assets/res/android/texture')}
ani_files = {f.lower() for f in os.listdir('apk_extracted/assets/res/android/animation')}
for h in heroes:
    missing = []
    for c in h.get('card', []):
        if c and (c.lower() + '.bundle') not in tex_files:
            missing.append('tex:' + c)
    slug = h['name'].lower().replace(' ', '')
    if not any(slug in a for a in ani_files):
        missing.append('ani')
    if missing or h['is_hide']:
        print(h['id'], h['name'], 'hide=' + str(h['is_hide']), 'missing=' + str(missing))
