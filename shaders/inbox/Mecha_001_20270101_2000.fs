/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking heavy steel gear mechanisms rotate around a glowing central plasma energy core.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float gearSdf(vec2 p, float r, float teeth, float t) {
    float a = atan(p.y, p.x);
    float d = length(p) - r;
    float teethMod = cos(a * teeth + t) * 0.08;
    return d - teethMod;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed * 0.4, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.5) * audioGain;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float coreGlow = 0.04 / (r + 0.05 * (1.0 - bass)) * (glow + 0.5 * bass);
    float g1 = gearSdf(uv, 0.4, gearTeeth, t * 2.0);
    float g2 = gearSdf(uv - vec2(0.35, 0.2), 0.25, gearTeeth * 0.75, -t * 2.66);
    float gearMask1 = smoothstep(0.01, 0.0, abs(g1) - 0.012);
    float gearMask2 = smoothstep(0.01, 0.0, abs(g2) - 0.009);
    vec3 col = vec3(0.0);
    col += primaryColor.rgb * coreGlow;
    col += vec3(0.7, 0.85, 1.0) * gearMask1 * (1.2 + bass);
    col += vec3(0.9, 0.6, 1.0) * gearMask2 * (0.8 + bass);
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
