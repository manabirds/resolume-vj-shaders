/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "pulseBeat", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;

    vec2 p = st * fluidScale;
    float pulse = sin(t * 2.0) * pulseBeat * 0.2;

    for (int i = 1; i < 5; i++) {
        float fi = float(i);
        vec2 newP = p;
        newP.x += (0.4 / fi) * sin(fi * viscosity * p.y + t + pulse + fi * 0.8);
        newP.y += (0.4 / fi) * cos(fi * viscosity * p.x + t - pulse + fi * 0.6);
        p = newP;
    }

    float dist = length(p);
    float caustics = abs(sin(p.x * 2.0) * cos(p.y * 2.0));
    caustics = pow(caustics, contrast);

    vec3 colA = vec3(0.5, 0.5, 0.5);
    vec3 colB = vec3(0.5, 0.5, 0.5);
    vec3 colC = vec3(1.0, 1.0, 1.0);
    vec3 colD = vec3(hueShift, hueShift + 0.33, hueShift + 0.67);

    vec3 color = palette(dist * 0.3 + t * 0.1, colA, colB, colC, colD);
    float biolum = (0.05 / (abs(sin(dist * 3.0 - t)) + 0.08)) * glowIntensity;
    vec3 finalColor = color * (caustics * 1.5 + biolum);

    float vig = 1.0 - smoothstep(0.4, 1.4, length(st));
    finalColor *= vig;

    gl_FragColor = vec4(finalColor, 1.0);
}