/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographic projection of 4D Hopf fibration linked great circles forms a floating torus halo with a guaranteed dark center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    
    // Enforce strictly transparent central logo zone
    if (r < uCenterGap * 0.85) {
        gl_FragColor = vec4(0.0);
        return;
    }

    float bass = pow(clamp(max(audioBass, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(max(audioMed, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(max(audioHigh, 0.0), 0.0, 1.0), 2.5) * uAudioGain;

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816 + med * 0.4;
    vec2 p = uv / uScale;

    vec3 col = vec3(0.0);
    const int FIBERS = 16;
    for (int i = 0; i < FIBERS; i++) {
        float phi = float(i) * (6.2831853 / float(FIBERS));
        // Hopf circle parameterization projected to 2D
        float torusPhase = phi + t;
        float cR = 0.52 + 0.08 * cos(torusPhase * 2.0 + t) + bass * 0.08;
        vec2 cCenter = vec2(cos(torusPhase), sin(torusPhase)) * (0.28 + 0.06 * sin(torusPhase * 3.0));

        float distRing = abs(length(p - cCenter) - cR);
        float lineW = 0.003 / (distRing + 0.002);
        lineW *= smoothstep(0.0, 0.03, distRing);

        // Spectral phase tint (cyan, violet, electric magenta)
        vec3 fiberCol = 0.5 + 0.5 * cos(phi * 2.0 + vec3(0.0, 1.2, 2.4) + high * 1.5);
        col += fiberCol * lineW * 0.12;
    }

    // Outer rim halo glow
    float haloDist = abs(r - uCenterGap - 0.22);
    col += vec3(0.1, 0.4, 0.8) * (0.006 / (haloDist + 0.006)) * uGlow;

    // Logo protection smooth mask
    col *= smoothstep(uCenterGap * 0.85, uCenterGap + 0.04, r);
    col *= smoothstep(1.2, 0.6, r);

    // Tonemap and Layer 3 Black Floor alpha
    col = acesApprox(col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
