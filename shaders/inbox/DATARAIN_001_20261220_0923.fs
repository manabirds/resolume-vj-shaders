/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Discrete Digital Data Rain Overlay",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 19.19;
    p *= p + p;
    return fract(p);
}

float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.x + p3.y) * p3.z);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    float colCoord = uv.x * uColumns;
    float colID = floor(colCoord);
    float colFractX = fract(colCoord) - 0.5;

    float colSeed = hash11(colID + 43.12);
    float colActive = step(1.0 - uDensity, colSeed);

    float fallSpeed = 0.8 + 1.2 * hash11(colID * 7.19);
    float fallTime = (TIME * uSpeed * 0.6 + tCirc.y * 0.05) * fallSpeed + colSeed * 100.0;
    float streamY = fract(uv.y * 0.6 + fallTime);

    float rowDiscretize = floor(uv.y * 36.0);
    float pixelDot = hash21(vec2(colID, rowDiscretize));
    float dotMask = step(0.25, pixelDot);

    float head = pow(clamp(streamY, 0.0, 1.0), 32.0);
    float tail = pow(clamp(streamY, 0.0, 1.0), 1.0 / max(uTailLength, 0.05)) * (1.0 - streamY);
    float shapeX = smoothstep(0.42, 0.1, abs(colFractX));

    float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.5;
    float intensity = (head * 3.0 + tail * 1.4) * colActive * shapeX * dotMask * (1.0 + audioFlash);

    vec3 headColor = vec3(0.85, 1.0, 1.0);
    vec3 tailColor = mix(vec3(0.0, 0.9, 0.5), vec3(0.0, 0.65, 0.9), sin(colID * 0.4 + hueShift * 6.28) * 0.5 + 0.5);
    vec3 col = head * headColor * 2.0 + tail * tailColor * 1.5;
    col *= colActive * shapeX * dotMask * (1.0 + audioFlash);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
