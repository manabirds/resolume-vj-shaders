/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Intricate Chladni standing-wave resonance filaments form delicate nodal patterns across a pure black field with expansive negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    uv *= uScale * 3.14159265;
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    float n = uModeN + sin(t) * 0.5;
    float m = uModeM + cos(t) * 0.5;
    
    float f = cos(n * uv.x) * cos(m * uv.y) - cos(m * uv.x) * cos(n * uv.y);
    vec2 grad = vec2(
        -n * sin(n * uv.x) * cos(m * uv.y) + m * sin(m * uv.x) * cos(n * uv.y),
        -m * cos(n * uv.x) * sin(m * uv.y) + n * cos(m * uv.x) * sin(n * uv.y)
    );
    
    float gradLen = max(length(grad), 0.0001);
    float dist = abs(f) / gradLen;
    
    float line = smoothstep(uLineWidth + audioMod * 0.02, 0.0, dist);
    vec3 col = vec3(0.1, 0.8, 1.0) * line * (1.2 + audioMod * 1.5);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
