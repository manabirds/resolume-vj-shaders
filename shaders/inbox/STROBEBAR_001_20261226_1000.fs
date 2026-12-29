/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A bilaterally mirrored overhead arena truss rig fires quantized parabolic blinder strobe cells in rapid sequential DMX chase patterns with sharp horizontal glare spikes over pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBeat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    p.x = abs(p.x);
    p.y += p.x * uBarAngle;
    
    float cell = p.x * uScale;
    float cellId = floor(cell);
    float cellLocal = fract(cell) - 0.5;
    
    float strobePhase = fract(t * 2.0 + cellId * 0.25);
    float flash = step(strobePhase, uStrobeDuty + audioBeat * 0.3);
    
    float barSdf = length(vec2(cellLocal, p.y)) - 0.05;
    float intensity = (0.015 / max(abs(barSdf), 0.002)) * flash * uGlow;
    
    vec3 col = vec3(0.9, 0.95, 1.0) * intensity;
    col += vec3(0.1, 0.5, 0.9) * intensity * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
