/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sleek celestial compass of slender degree rings, diamond cardinal pointers, and tilted elliptical planetary orbits rotates gently over wide pitch-black negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float ring1 = abs(r - 0.45);
    float ring2 = abs(r - 0.30);
    float ticks = abs(sin(theta * uTicks)) * step(0.28, r) * step(r, 0.47);
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float orbits = 0.0;
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float ang = t * (fi + 1.0) * 0.5 + fi * 1.57;
        vec2 rotUV = vec2(uv.x * cos(ang) - uv.y * sin(ang), (uv.x * sin(ang) + uv.y * cos(ang)) / (0.3 + uTilt));
        float ell = abs(length(rotUV) - (0.2 + fi * 0.08));
        orbits += smoothstep(0.015, 0.0, ell);
    }
    
    float pattern = smoothstep(0.01, 0.0, min(ring1, ring2)) + ticks * 0.5 + orbits;
    vec3 col = vec3(1.0, 0.85, 0.4) * pattern * (1.0 + audioMod * 2.0);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
