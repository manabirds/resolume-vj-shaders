/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "metallicShine", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 60.0 },
    { "NAME": "reticleZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= reticleZoom;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + audioBass * 0.8);

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float gear1 = abs(r - 0.65) - 0.035 - 0.015 * sin(a * gearTeeth + t * 2.0);
    float gear2 = abs(r - 0.45) - 0.025 - 0.012 * sin(a * (gearTeeth * 0.75) - t * 2.0);
    float coreRing = abs(r - 0.22) - 0.015;
    float centerLaser = smoothstep(0.06, 0.01, r);

    float teethBlade = abs(sin(a * 4.0 + t)) * smoothstep(0.4, 0.7, r) * smoothstep(0.72, 0.68, r);
    float spokes = smoothstep(0.02, 0.005, abs(sin(a * 6.0 - t * 0.5)) * r) * smoothstep(0.2, 0.6, r);

    vec2 eps = vec2(0.008, 0.0);
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.75));
    float h = smoothstep(0.03, 0.0, gear1) + smoothstep(0.02, 0.0, gear2) + smoothstep(0.015, 0.0, coreRing);
    float hx = smoothstep(0.03, 0.0, abs(length(uv + eps.xy) - 0.65) - 0.035 - 0.015 * sin(atan(uv.y, uv.x + eps.x) * gearTeeth + t * 2.0));
    float hy = smoothstep(0.03, 0.0, abs(length(uv + eps.yx) - 0.65) - 0.035 - 0.015 * sin(atan(uv.y + eps.x, uv.x) * gearTeeth + t * 2.0));
    vec3 norm = normalize(vec3(hx - h, hy - h, 0.2));
    float spec = pow(max(dot(reflect(-vec3(0.0, 0.0, 1.0), norm), lightDir), 0.0), metallicShine);

    vec3 cyanLaser = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 1.6, 3.2));
    vec3 goldLaser = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(1.2, 2.8, 0.4));

    vec3 col = vec3(0.0);
    col += smoothstep(0.04, 0.0, gear1) * (cyanLaser * 0.8 + spec * 1.5);
    col += smoothstep(0.03, 0.0, gear2) * (goldLaser * 0.9 + spec * 1.2);
    col += smoothstep(0.02, 0.0, coreRing) * cyanLaser * 2.0;
    col += spokes * goldLaser * 0.6;
    col += teethBlade * cyanLaser * 1.2;
    col += centerLaser * vec3(1.0, 1.0, 1.0) * (2.0 + beat * 2.0);

    float reticle = smoothstep(0.005, 0.001, min(abs(uv.x), abs(uv.y))) * smoothstep(0.85, 0.6, r);
    col += reticle * cyanLaser * 0.8;

    col *= glowIntensity;
    col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
