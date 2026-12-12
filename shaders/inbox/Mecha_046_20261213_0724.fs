/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Sci-Fi Reactor Gear & Core Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "reticleSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "energyColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass) * corePulse;

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float outerRot = t * 0.5;
    float outerTeeth = sin((a + outerRot) * gearTeeth) * 0.035;
    float outerGear = abs(r - (0.65 + outerTeeth)) - 0.015;

    float innerRot = -t * 0.75;
    float innerTeeth = sin((a + innerRot) * (gearTeeth * 0.75)) * 0.025;
    float innerGear = abs(r - (0.42 + innerTeeth)) - 0.012;

    float reticleRot = t * reticleSpeed;
    float reticleLines = abs(fract((a + reticleRot) / (3.14159265 / 2.0)) - 0.5) * r;
    float reticle = step(reticleLines, 0.005) * step(0.15, r) * step(r, 0.68);

    float gears = min(max(0.0, outerGear), max(0.0, innerGear));
    float gearBeam = 0.004 / (gears + 0.005);

    float core = 0.015 / (abs(r - 0.18 - beat * 0.05) + 0.01);
    float coreCenter = (0.02 / (r + 0.03)) * (1.0 + beat * 1.5);

    vec3 lightPos = vec3(cos(t) * 0.5, sin(t) * 0.5, 0.4);
    vec3 norm = normalize(vec3(uv * 1.5, 0.35));
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);

    vec3 col = energyColor.rgb * (gearBeam * 0.8 + core * 1.2 + coreCenter * 1.5 + reticle * 0.7);
    col += vec3(0.9, 0.95, 1.0) * spec * (gearBeam * 0.5);
    col *= coreGlow;

    float mask = smoothstep(0.85, 0.2, r);
    col *= mask;

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
