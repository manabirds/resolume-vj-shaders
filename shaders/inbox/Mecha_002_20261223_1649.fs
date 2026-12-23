/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Reactor Core [Layer4]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "bladeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "plasmaIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "reticleSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioSurge", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * audioSurge;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float gear1 = sin(a * 16.0 + t * 2.0) * 0.015;
    float ring1 = abs(r - (0.35 + gear1)) - 0.015;
    float gear2 = sin(a * 24.0 - t * 3.0) * 0.01;
    float ring2 = abs(r - (0.42 + gear2)) - 0.01;
    float turbine = cos(a * bladeCount + t) * step(0.18, r) * step(r, 0.32);

    vec3 mechCol = vec3(0.0);
    if (ring1 < 0.0 || ring2 < 0.0 || turbine > 0.3) {
        vec3 norm = normalize(vec3(cos(a), sin(a), 0.5));
        vec3 light = normalize(vec3(sin(t), cos(t), 1.0));
        float diff = max(dot(norm, light), 0.1);
        float spec = pow(max(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0), 20.0);
        mechCol = vec3(0.2, 0.25, 0.3) * diff + vec3(0.9) * spec;
    }

    float corePlasma = 0.018 / (abs(r - 0.12) + 0.005) * plasmaIntensity * (1.0 + bass * 2.0);
    float laserReticle = smoothstep(0.006, 0.0, abs(sin(a * 4.0 + t * reticleSpeed))) * step(0.25, r) * step(r, 0.48);
    vec3 energyCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.2831853 + hueShift * 6.2831853 + t * 0.2);

    vec3 col = mechCol + energyCol * corePlasma + vec3(0.0, 0.9, 1.0) * laserReticle * (0.8 + bass);
    col *= smoothstep(0.55, 0.05, r);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
