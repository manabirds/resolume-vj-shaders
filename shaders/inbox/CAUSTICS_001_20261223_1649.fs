/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Optical Caustics and Crystal Refraction with Chromatic Dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float causticChannel(vec2 p, float t, float offset) {
    vec2 ip = p + vec2(offset);
    for (int i = 1; i <= 3; i++) {
        float fi = float(i);
        ip.x += (uWarp / fi) * sin(fi * ip.y + t);
        ip.y += (uWarp / fi) * cos(fi * ip.x + t);
    }
    float d = sin(ip.x + ip.y) * 0.5;
    return pow(1.0 / (abs(d) + 0.015), uGlow * 0.45);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale * (1.0 - kick * 0.15);

    // Separate chromatic channels for dispersion
    float rChan = causticChannel(p, t, -uDispersion);
    float gChan = causticChannel(p, t, 0.0);
    float bChan = causticChannel(p, t, uDispersion);

    vec3 col = vec3(rChan * 0.035, gChan * 0.05, bChan * 0.065);
    col *= (1.0 + kick * 2.0);

    // Tint toward deep ocean and turquoise
    col *= vec3(0.5, 0.9, 1.0);
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
