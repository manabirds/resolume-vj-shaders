/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Inferno Thermography Field [Layer4]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 ironbow(float t) {
    t = clamp(t, 0.0, 1.0);
    vec3 c0 = vec3(0.05, 0.05, 0.3);
    vec3 c1 = vec3(0.5, 0.0, 0.6);
    vec3 c2 = vec3(0.9, 0.1, 0.1);
    vec3 c3 = vec3(1.0, 0.6, 0.0);
    vec3 c4 = vec3(1.0, 1.0, 0.8);
    if (t < 0.25) return mix(c0, c1, t * 4.0);
    if (t < 0.50) return mix(c1, c2, (t - 0.25) * 4.0);
    if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
    return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float f = 0.0;
    f += 0.50 * sin(p.x * 1.5 + sin(p.y * 1.2 + t));
    f += 0.25 * cos(p.y * 2.3 + sin(p.x * 1.7 - t));
    f += 0.15 * sin((p.x + p.y) * 2.8 + t * 1.4);
    f += 0.10 * cos(length(p) * 4.0 - t * 2.0);

    float temp = clamp(f * 0.5 + 0.5 + uHeatBias + bass * 0.3, 0.0, 1.0);
    float contour = abs(fract(temp * 10.0) - 0.5) * 2.0;
    float contourLine = (1.0 - smoothstep(0.0, 0.15, contour)) * uContourBoost;

    vec3 col = ironbow(fract(temp + hueShift));
    col += vec3(1.0, 0.9, 0.8) * contourLine * (0.8 + bass);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
