/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Domain-Warped Psychedelic Aurora Fluid Vortex Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpComplexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "vortexSwirl", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "saturationBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    float r = length(uv);
    float a = atan(uv.y, uv.x) + r * vortexSwirl;
    vec2 p = vec2(cos(a), sin(a)) * r * warpComplexity;

    // Recursive domain warp with loop closure
    vec2 q = vec2(
        sin(p.x + loopCirc.x * 2.0 + p.y),
        cos(p.y + loopCirc.y * 2.0 + p.x)
    );
    vec2 warp = vec2(
        sin(q.x * 2.5 + loopCirc.y * 1.5 + beat),
        cos(q.y * 2.5 + loopCirc.x * 1.5 + beat)
    );

    float pattern = sin(p.x * 1.5 + warp.x * 3.0 + t) * cos(p.y * 1.5 + warp.y * 3.0 + t);
    pattern = pattern * 0.5 + 0.5;

    // Psychedelic Cosine Gradient
    vec3 cA = vec3(0.5, 0.5, 0.5);
    vec3 cB = vec3(0.5, 0.5, 0.5);
    vec3 cC = vec3(1.0, 1.0, 1.0);
    vec3 cD = vec3(0.0, 0.33, 0.67) + hueShift;
    vec3 col = cA + cB * cos(6.2831853 * (cC * pattern + cD));

    // Vignette and center radiant boost
    float vig = smoothstep(1.3, 0.2, r);
    float centerCore = (0.02 + 0.015 * beat) / (r + 0.025);
    col = col * vig * colorSaturation + vec3(centerCore * 0.4);

    col = clamp(col, 0.0, 1.3);
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(col, 1.0);
}
