/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Cyber Data Stream [Layer4]",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec3 palette(float t, float shift) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0 + shift, 0.33 + shift, 0.67 + shift);
    return a + b * cos(6.2831853 * (c * t + d));
}

float sampleStream(vec2 p, float t) {
    float colIndex = floor(p.x * streamDensity);
    float colHash = hash11(colIndex + 12.34);
    float colSpeed = 1.0 + colHash * 2.0;
    float y = p.y * 3.0 + t * colSpeed + colHash * 10.0;
    float gridY = floor(y * 8.0);
    float cellHash = hash21(vec2(colIndex, gridY));
    float activeBit = step(0.65, cellHash);
    float streamY = fract(y * 0.5);
    float head = pow(1.0 - streamY, 5.0) * activeBit;
    float bar = smoothstep(0.05, 0.0, abs(fract(p.x * streamDensity) - 0.5) - 0.35);
    return head * bar * (1.0 + 1.5 * audioHigh);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));

    float sliceRow = floor((uv.y + tCircle.y * 0.08) * sliceFrequency);
    float sliceHash = hash11(sliceRow + floor(t * 2.0));
    float sliceOffset = 0.0;
    if (sliceHash > 0.65) {
        sliceOffset = (hash11(sliceRow * 3.7) - 0.5) * glitchIntensity * 0.15;
        sliceOffset *= (1.0 + 2.0 * audioBass);
    }

    vec2 uvShifted = uv + vec2(sliceOffset, 0.0);
    float split = rgbSplit * (1.0 + 1.2 * audioBass);

    float rChan = sampleStream(uvShifted + vec2(split, 0.0), t);
    float gChan = sampleStream(uvShifted, t);
    float bChan = sampleStream(uvShifted - vec2(split, 0.0), t);

    float wave = sin(uv.y * 12.0 + tCircle.x * 4.0) * cos(uv.x * 8.0 - tCircle.y * 3.0);
    vec3 baseCol = palette(uv.y * 0.5 + tCircle.y * 0.2 + wave * 0.2, hueShift);
    vec3 streamCol = vec3(rChan, gChan, bChan) * baseCol * 2.2;

    float gridLine = smoothstep(0.04, 0.0, abs(fract(uv.y * 30.0) - 0.5) - 0.45) * 0.08;
    vec3 finalCol = streamCol + vec3(gridLine * 0.4, gridLine * 0.8, gridLine);
    finalCol += vec3(0.02, 0.015, 0.04);

    if (strobe > 0.01) {
        float flash = step(0.92, fract(TIME * 8.0)) * strobe * 0.25;
        finalCol += flash;
    }

    finalCol = finalCol / (1.0 + finalCol * 0.6);
    gl_FragColor = vec4(finalCol, 1.0);
}
