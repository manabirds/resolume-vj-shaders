/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous three-dimensional Lissajous ribbons weave slowly through pitch-black emptiness while offset afterglow echoes trail delicately behind every turning inflection point.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const float TWO_PI = 6.2831853;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMidBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    for (int i = 0; i < 48; i++) {
        float segT = float(i) / 48.0 * TWO_PI;
        float x = 0.45 * sin(uFreqA * segT + t);
        float y = 0.45 * sin(uFreqB * segT + t * 0.7);
        vec2 pt = vec2(x, y);
        
        float d = length(uv - pt);
        minDist = min(minDist, d);
    }
    
    float ribbon = smoothstep(uGlow * (1.0 + audioMidBoost), 0.0, minDist);
    col += mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), 0.5 + 0.5 * sin(t)) * ribbon * 1.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
