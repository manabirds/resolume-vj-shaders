/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric stage blinder strobe light bars", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": -1.57, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    vec2 p = abs(uv);
    float c = cos(uBarAngle), s = sin(uBarAngle);
    mat2 rot = mat2(c, -s, s, c);
    vec2 rp = rot * p;
    float cellId = floor(rp.y * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    float flash = step(1.0 - uStrobeDuty, fract(TIME * uSpeed + cellHash));
    float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float bar = smoothstep(0.05, 0.0, abs(rp.x - 0.3)) * flash;
    vec3 col = vec3(0.9, 0.95, 1.0) * bar * uGlow * (1.0 + audioFlash * 3.0);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
