/*{
  "DESCRIPTION": "Controlled digital glitch blocks with CRT scanlines and chromatic aberration for Layer 3 overlays",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockSize", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "glitchDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaAberration", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineIntensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = TIME * speed;

    float rows = blockSize;
    float rowId = floor(uv.y * rows);
    float rowNoise = hash21(vec2(rowId, floor(t * 4.0)));
    
    float glitchTrigger = step(1.0 - glitchDensity, rowNoise);
    float shift = (hash21(vec2(rowId, floor(t * 8.0))) - 0.5) * 0.25 * glitchTrigger;
    
    vec2 glitchUv = uv;
    glitchUv.x += shift;

    float centerDist = abs(uv.x - 0.5);
    float mask = smoothstep(0.5, 0.5 - beamWidth * 0.45, centerDist);

    float ca = chromaAberration * 0.015 * (1.0 + glitchTrigger * 2.0);
    
    float r = hash21(floor((glitchUv + vec2(ca, 0.0)) * vec2(rows * 2.0, rows)) + floor(t * 6.0));
    float g = hash21(floor(glitchUv * vec2(rows * 2.0, rows)) + floor(t * 6.0));
    float b = hash21(floor((glitchUv - vec2(ca, 0.0)) * vec2(rows * 2.0, rows)) + floor(t * 6.0));

    vec3 col = vec3(step(0.68, r), step(0.68, g), step(0.68, b));
    
    vec3 baseHsv = vec3(fract(hueShift + uv.y * 0.25), 0.75, 1.0);
    vec3 tintedCol = hsv2rgb(baseHsv) * col;

    float scanline = sin(uv.y * RENDERSIZE.y * 0.7) * 0.5 + 0.5;
    scanline = mix(1.0, scanline, scanlineIntensity);
    tintedCol *= scanline;
    tintedCol *= mask;
    
    float alpha = clamp(max(max(tintedCol.r, tintedCol.g), tintedCol.b), 0.0, 1.0);
    gl_FragColor = vec4(tintedCol, alpha);
}