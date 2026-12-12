/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "folds", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "iterations", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.15, 0.45, 0.75);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass) * pulse;

    float a = atan(uv.y, uv.x);
    float r = length(uv);

    float segment = 6.2831853 / floor(folds);
    a = abs(mod(a + segment * 0.5, segment) - segment * 0.5);
    vec2 p = vec2(cos(a), sin(a)) * r;

    float d = 1e5;
    float scale = 1.0 + beat * 0.2;
    p *= scale;

    for (int i = 0; i < 6; i++) {
        if (float(i) >= iterations) break;
        float ang = t * 0.5 + float(i) * 0.3927;
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        p = abs(rot * p) - vec2(0.22, 0.15);
        float lineDist = abs(length(p) - 0.18);
        d = min(d, lineDist);
    }

    float beam = lineWidth / (d + lineWidth * 0.8);
    beam = pow(beam, 1.3) * glowIntensity;

    vec3 col = palette(r * 1.5 - t * 0.2 + hueShift) * beam;
    col += vec3(0.8, 0.9, 1.0) * pow(beam * 0.6, 2.0);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
