/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Digital Pixel Data Rain",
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
    return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(23.14, 85.91))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float colId = floor((uv.x + 1.0) * uColumns * 0.5);
    float colHash = hash11(colId * 13.37);
    if (colHash > uDensity) {
        gl_FragColor = vec4(0.0);
        return;
    }

    float fallSpeed = 0.6 + colHash * 0.8;
    float phaseShift = colHash * 8.0;
    float loopT = mod(TIME * uSpeed * fallSpeed + phaseShift, 8.0) / 8.0;
    float yHead = 0.6 - loopT * 1.6;
    float distAbove = yHead - uv.y;

    vec3 col = vec3(0.0);
    if (distAbove >= 0.0 && distAbove < uTailLength) {
        float tailNorm = distAbove / uTailLength;
        float pixelY = floor(uv.y * 90.0);
        float charGlitch = hash21(vec2(colId, pixelY + floor(TIME * 6.0)));
        float trailGrad = exp(-tailNorm * 4.0) * step(0.2, charGlitch);
        float headPulse = smoothstep(0.025, 0.0, distAbove);
        float highBoost = 1.0 + 3.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

        vec3 tailCol = mix(vec3(0.0, 1.0, 0.6), vec3(0.0, 0.5, 0.7), tailNorm);
        col = tailCol * trailGrad + vec3(0.8, 1.0, 1.0) * headPulse * 2.0;
        col *= highBoost;
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
