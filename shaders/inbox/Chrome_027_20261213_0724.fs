/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome Sheen",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "waveScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "rainbowSheen", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float heightField(vec2 p, float t, vec2 tCirc) {
    float h = sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
    h += 0.5 * sin(p.x * 4.0 - tCirc.y + h) * cos(p.y * 4.0 + tCirc.x);
    h += 0.25 * sin(dot(p, vec2(3.0, 3.0)) + t * 2.0);
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * pulse;

    vec2 p = uv * waveScale;
    float eps = 0.015;
    float hC = heightField(p, t, tCirc);
    float hR = heightField(p + vec2(eps, 0.0), t, tCirc);
    float hU = heightField(p + vec2(0.0, eps), t, tCirc);

    vec3 normal = normalize(vec3((hR - hC) / eps, (hU - hC) / eps, 0.65 - beat * 0.15));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 lightDir = normalize(vec3(tCirc.x * 1.5, tCirc.y * 1.5, 1.0));

    float diff = max(dot(normal, lightDir), 0.0);
    vec3 refl = reflect(-lightDir, normal);
    float spec = pow(max(dot(refl, viewDir), 0.0), specularGloss);
    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

    vec3 env = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.2831853 + normal.xyy * 2.5 + hueShift * 6.28);
    vec3 chrome = mix(vec3(0.12, 0.14, 0.16), vec3(0.92, 0.95, 0.98), diff * 0.7 + spec * 0.8);
    chrome += env * fresnel * rainbowSheen;
    chrome += spec * 0.7;

    gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
