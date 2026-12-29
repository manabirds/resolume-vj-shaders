/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing polar rose-curve lotus mandala for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 5; i++) {
        if (float(i) >= uLayers) continue;
        float fi = float(i);
        float rotDir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
        float layerTheta = theta + t * rotDir * (0.5 + fi * 0.2);
        float radius = 0.35 + fi * 0.08 + audio * 0.1;
        float rose = abs(r - radius * abs(cos(uPetals * layerTheta)));
        float glow = uGlow / (rose + 0.001);
        vec3 layerCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), fi / max(uLayers, 1.0));
        if (fi == 0.0) layerCol = vec3(1.0, 0.9, 0.3);
        col += layerCol * glow * (0.8 + audio * 1.5);
    }
    col = smoothstep(0.02, 0.08, col);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
