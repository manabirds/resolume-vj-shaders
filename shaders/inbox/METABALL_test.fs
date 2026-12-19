/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "METABALL test shader - Liquid chrome metaballs with analytical normals (Layer 4)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(TAU * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TAU;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    int count = int(clamp(uBlobCount + 0.5, 3.0, 10.0));
    float phi = 0.0;
    vec2 grad = vec2(0.0);

    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        float phaseOff = fi * 0.62831853;
        vec2 center = vec2(
            0.38 * cos(t + phaseOff) + 0.12 * sin(2.0 * t + fi * 1.7),
            0.34 * sin(t * 1.0 + fi * 1.3) + 0.14 * cos(2.0 * t - phaseOff)
        );
        float rad = (0.11 + 0.04 * sin(fi * 2.1 + t)) * (1.0 + audioKick * 0.35);
        vec2 d = uv - center;
        float denom = dot(d, d) + 0.0025;
        float contrib = (rad * rad) / denom;
        phi += contrib;
        // Analytical gradient of rad^2 / (dot(d, d) + eps)
        grad += -2.0 * contrib * d / denom;
    }

    float thresh = 1.0 / max(uSmoothness * 5.5, 0.1);
    float mask = smoothstep(thresh - 0.18, thresh + 0.18, phi);

    // Pseudo-3D normal from analytical gradient (zero 2x2 block quantization)
    float z = max(0.35, 1.8 / (length(grad) + 0.6));
    vec3 N = normalize(vec3(-grad * 0.12, z));
    vec3 I = normalize(vec3(uv * 0.4, -1.0));
    vec3 R = reflect(I, N);

    // Procedural studio-light Cosine Palette (silver -> neon cyan -> violet)
    float envParam = R.x * 0.45 + R.y * 0.55 + 0.5;
    vec3 chromeCol = cosinePalette(
        envParam,
        vec3(0.55, 0.60, 0.70),
        vec3(0.45, 0.45, 0.50),
        vec3(1.0, 1.0, 1.0),
        vec3(0.05, 0.20, 0.45)
    );
    chromeCol = pow(clamp(chromeCol, 0.0, 1.0), vec3(uChromeContrast));

    // Neon rim light
    float fresnel = pow(1.0 - clamp(dot(N, -I), 0.0, 1.0), 3.0);
    vec3 rimCol = mix(vec3(0.0, 0.95, 1.0), vec3(0.68, 0.22, 1.0), 0.5 + 0.5 * R.y);
    vec3 blobCol = chromeCol + rimCol * fresnel * (1.1 + audioKick * 1.2);

    // Dark atmospheric backdrop for Layer 4
    vec3 bgCol = vec3(0.02, 0.02, 0.05) + vec3(0.03, 0.05, 0.10) * clamp(phi * 0.15, 0.0, 1.0);
    vec3 col = mix(bgCol, blobCol, mask);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
