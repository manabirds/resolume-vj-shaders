/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Neon Plasma Vortex Warp",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirl", "TYPE": "float", "DEFAULT": 2.8, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.00, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) * zoom;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * pulse;

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    vec2 tCirc = vec2(cos(t), sin(t));
    float theta = a + swirl * sin(r * 2.5 - t + beat * 0.5);
    vec2 p = vec2(r * cos(theta), r * sin(theta));

    float w1 = sin(p.x * 3.0 + tCirc.x * 2.0) + cos(p.y * 3.0 + tCirc.y * 2.0);
    float w2 = sin(p.y * 4.0 - tCirc.y * 2.0 + w1) + cos(p.x * 4.0 - tCirc.x * 2.0 + w1);
    float field = sin(w1 + w2 + r * 3.0 + beat);

    float rings = abs(sin(r * 8.0 - t * 2.0 + field * 1.5));
    float glow = pow(0.08 / (rings + 0.05), 1.2);

    vec3 col = palette(field * 0.25 + r * 0.2 + hueShift + t * 0.1);
    col = col * (0.6 + 0.4 * glow) * glowIntensity;

    float gray = dot(col, vec3(0.299, 0.587, 0.114));
    col = mix(vec3(gray), col, saturation);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
