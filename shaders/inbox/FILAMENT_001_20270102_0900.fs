/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp branching plasma discharge veins leap diagonally between opposing frame corners, splitting into jittering fractal tendrils across pitch-black darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSnap = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale + vec2(sin(t), cos(t * 0.8)) * 0.2;
    float n = sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t);
    float ridged = 1.0 - abs(n);
    float vein = pow(ridged, uTightness) * (1.0 + audioSnap * 3.0);
    
    vec3 col = vec3(0.0, 0.85, 1.0) * vein * 2.0;
    col += vec3(0.8, 0.95, 1.0) * smoothstep(0.7, 0.9, vein);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
