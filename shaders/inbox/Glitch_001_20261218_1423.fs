/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "rgbShift", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sampleData(vec2 p, float t) {
    vec2 grid = vec2(floor(p.x * dataDensity), floor(p.y * sliceDensity));
    float h = hash12(grid + vec2(floor(t * 8.0), 0.0));
    if (h > 0.65) {
        float charPos = fract(p.x * dataDensity);
        float linePos = fract(p.y * sliceDensity);
        float d = step(0.15, charPos) * step(charPos, 0.85) * step(0.2, linePos) * step(linePos, 0.8);
        return d * smoothstep(0.65, 0.95, h);
    }
    return 0.0;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    float rad = t * 0.78539816;
    vec2 loopOsc = vec2(cos(rad), sin(rad));

    float sliceY = floor((uv.y + 1.0) * 0.5 * sliceDensity);
    float sliceRand = hash12(vec2(sliceY, floor(t * 4.0)));
    float shiftAmount = (sliceRand > 0.75) ? (sliceRand - 0.75) * 4.0 * rgbShift : 0.0;
    shiftAmount *= 1.0 + audioHigh * 1.5;

    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    shiftAmount += beatPulse * 0.02;

    vec2 uvR = uv + vec2(shiftAmount, loopOsc.x * 0.01);
    vec2 uvG = uv + vec2(0.0, loopOsc.y * 0.005);
    vec2 uvB = uv - vec2(shiftAmount, -loopOsc.x * 0.01);

    float r = sampleData(uvR, t);
    float g = sampleData(uvG, t + 0.25);
    float b = sampleData(uvB, t + 0.5);

    float beam = exp(-abs(uv.y + sin(uv.x * 4.0 + rad) * 0.1) * 30.0) * (0.8 + 0.5 * audioBass);
    vec3 baseCol = vec3(r + beam * 0.3, g + beam * 0.8, b + beam * 1.0) * glowIntensity;

    vec3 hsv = vec3(fract(hueShift + 0.5), 0.85, 1.0);
    vec3 tint = hsv2rgb(hsv);
    vec3 col = baseCol * tint * 1.4;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
