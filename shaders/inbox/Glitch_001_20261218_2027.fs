/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSliceFreq", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float cyberPattern(vec2 p, float t) {
    float bands = step(0.65, sin(p.y * 30.0 + t * 12.0));
    float data = step(0.7, fract(sin(floor(p.y * 20.0) * 78.23 + floor(p.x * 25.0) * 12.98)));
    float scan = sin(p.y * 120.0 - t * 24.0) * 0.2 + 0.8;
    return (bands * 0.6 + data * 0.8) * scan;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float sliceID = floor(uv.y * uSliceFreq);
    float sliceRand = hash11(sliceID + floor(t * 12.0));
    float shift = (sliceRand - 0.5) * step(0.65, sliceRand) * uSplitAmount;
    shift += pow(clamp(audioHigh, 0.0, 1.0), 2.0) * 0.05;
    
    vec2 uvR = uv + vec2(shift, 0.0);
    vec2 uvG = uv + vec2(shift * 0.2, 0.0);
    vec2 uvB = uv - vec2(shift, 0.0);
    
    float r = cyberPattern(uvR, t);
    float g = cyberPattern(uvG, t + 0.3);
    float b = cyberPattern(uvB, t + 0.6);
    
    vec3 col = vec3(r, g, b);
    vec3 tint = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
    col *= tint * primaryColor.rgb * 1.4;
    
    gl_FragColor = vec4(col, 1.0);
}
