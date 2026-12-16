/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical Caustics & Crystal Chromatic Dispersion Layer 4 Main Visual Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

float causticChannel(vec2 uv, float t, float channelOffset) {
    vec2 p = uv * uScale + vec2(channelOffset);
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.4;

    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        vec2 shift = vec2(cos(t + fi * 1.4), sin(t + fi * 1.1)) * (uWarp + kick);
        p += shift * 0.25;
        p = vec2(sin(p.y + shift.x), cos(p.x + shift.y)) * 1.4;
    }

    float d = sin(p.x + p.y) * cos(p.y - p.x);
    return pow(0.04 / (abs(d) + 0.02), uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

    float r = causticChannel(uv, t, -uDispersion);
    float g = causticChannel(uv, t, 0.0);
    float b = causticChannel(uv, t, uDispersion);

    vec3 col = vec3(r, g, b);
    col += vec3(0.0, 0.5, 0.8) * g * 0.5;
    col += vec3(0.8, 0.1, 0.5) * r * 0.4;

    col = hueRotate(col, uHueShift);
    gl_FragColor = vec4(col, 1.0);
}
