/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float pseudoHash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float pattern(vec2 uv, float t) {
    vec2 st = uv * vec2(20.0, 40.0);
    vec2 id = floor(st);
    float n = pseudoHash(id);
    float line = sin(st.y + t * (10.0 + n * 20.0));
    float block = step(0.6, sin(st.x + n * 6.28318));
    return clamp(line * block * (0.5 + 0.5 * sin(t + n * 6.28)), 0.0, 1.0);
}

void main() {
    vec2 aspectUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 loopVec = vec2(cos(t), sin(t));
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
    float sliceId = floor(aspectUV.y * sliceDensity);
    float sliceNoise = pseudoHash(vec2(sliceId, floor(t * 2.0)));
    float shift = step(0.6, sliceNoise) * sin(sliceId * 13.0 + loopVec.x * 4.0) * glitchIntensity * 0.1 * (1.0 + beat * 0.5);
    
    vec2 uvR = aspectUV + vec2(shift + rgbSplit * (1.0 + audioHigh), 0.0);
    vec2 uvG = aspectUV + vec2(shift, 0.0);
    vec2 uvB = aspectUV + vec2(shift - rgbSplit * (1.0 + audioHigh), 0.0);
    
    float r = pattern(uvR, t);
    float g = pattern(uvG, t + 0.5);
    float b = pattern(uvB, t + 1.0);
    
    vec3 baseCol = vec3(r, g, b);
    vec3 neon = hsv2rgb(vec3(hueShift + aspectUV.x * 0.2 + loopVec.y * 0.1, 0.8, 1.0));
    vec3 col = baseCol * neon * glowIntensity;
    
    float grid = step(0.95, fract(aspectUV.x * 30.0)) + step(0.95, fract(aspectUV.y * 30.0));
    col += vec3(grid * 0.15) * neon;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
