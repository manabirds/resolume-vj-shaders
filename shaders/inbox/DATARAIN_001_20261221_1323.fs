/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural Digital Data Rain Cascades",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float highBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + audioHigh * 0.5;

    float colIndex = floor((uv.x + 1.0) * 0.5 * uColumns);
    float colRand = hash11(colIndex * 19.37);
    vec3 col = vec3(0.0);

    if (colRand < uDensity) {
        float dropSpeed = (0.5 + 0.8 * hash11(colIndex * 31.17)) * uSpeed;
        float loopT = mod(TIME * dropSpeed + hash11(colIndex * 71.3) * 8.0, 8.0) / 8.0;
        float headY = 0.6 - loopT * 1.3;

        // Discretize vertical into small pixel bars
        float barY = floor(uv.y * 70.0) / 70.0;
        float distToHead = headY - barY;

        if (distToHead >= 0.0 && distToHead < uTailLength) {
            float tail = 1.0 - (distToHead / uTailLength);
            tail = pow(tail, 2.0);

            // Pixel bar horizontal centering
            float colFrac = fract((uv.x + 1.0) * 0.5 * uColumns) - 0.5;
            float xMask = smoothstep(0.42, 0.28, abs(colFrac));
            float yMask = smoothstep(0.48, 0.25, abs(fract(uv.y * 70.0) - 0.5));

            float headGlow = smoothstep(0.02, 0.0, distToHead);
            vec3 cTail = mix(vec3(0.0, 0.4, 0.3), vec3(0.0, 1.0, 0.7), tail);
            vec3 cHead = vec3(0.9, 1.0, 1.0) * headGlow * (2.0 + highBoost * 2.5);

            col = (cTail * tail + cHead) * xMask * yMask;
        }
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
