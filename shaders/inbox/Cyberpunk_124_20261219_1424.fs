/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGateSize", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "uBloomWidth", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(abs(p.x) * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float loopT = mod(TIME * uSpeed, 8.0);

    vec3 col = vec3(0.0);

    for (int i = 0; i < 8; i++) {
        float zProgress = fract((loopT * 0.5 + float(i)) / 8.0);
        float z = 1.0 - zProgress;
        float scale = 1.0 / max(z, 0.05);
        
        float rotAngle = zProgress * uTwist * 3.14159265;
        float cr = cos(rotAngle);
        float sr = sin(rotAngle);
        vec2 rUV = vec2(cr * uv.x - sr * uv.y, sr * uv.x + cr * uv.y);

        float d = abs(hexDist(rUV * scale) - uGateSize * (1.0 + aud * 0.3));
        float gate = exp(-d * uBloomWidth) * z;
        float core = exp(-d * (uBloomWidth * 3.0)) * z * 1.5;

        vec3 gateCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.05, 0.7), zProgress);
        col += gateCol * gate + vec3(1.0) * core;
    }

    // Tone mapping to prevent burn-out
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
