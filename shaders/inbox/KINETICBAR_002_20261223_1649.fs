/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic stage lighting rig of symmetric glowing bars for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 p = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float yPos = (fi - uBarCount * 0.5) * (uSpread / max(uBarCount, 1.0));
        float tilt = sin(t + fi * 0.5) * 0.2;
        vec2 barUV = p - vec2(0.25, yPos + tilt);
        float d = length(max(abs(barUV) - vec2(0.18, 0.015), 0.0));
        float flash = step(0.5, sin(t * 4.0 + fi) * uStrobe + (1.0 - uStrobe));
        float glow = 0.002 / (d * d + 0.0001);
        vec3 barCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.6, 0.1), fi / max(uBarCount, 1.0));
        col += barCol * glow * flash * (0.8 + audio * 2.5);
    }
    col = smoothstep(0.02, 0.08, col);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
