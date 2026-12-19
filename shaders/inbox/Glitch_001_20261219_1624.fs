/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Impact Cybernetic RGB Glitch Data Stream",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uBlockDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uShiftAmount", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) { return fract(sin(p * 78.233) * 43758.5453123); }

float pattern(vec2 p, float t) {
    vec2 id = floor(p * 6.0);
    float h = hash11(id.x * 37.0 + id.y * 11.0 + floor(t * 4.0));
    return step(0.65, h) * sin(p.y * 30.0 + t * 10.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    float slice = floor(uv.y * uBlockDensity);
    float sliceHash = hash11(slice + floor(t * 8.0));
    float displacement = (sliceHash > 0.75 ? (sliceHash - 0.75) * 4.0 : 0.0) * (uShiftAmount + bass * 0.08);
    
    vec2 uvR = uv + vec2(displacement, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(displacement, 0.0);

    float r = pattern(uvR, t);
    float g = pattern(uvG, t * 1.1);
    float b = pattern(uvB, t * 0.9);

    float scanline = sin(uv.y * 220.0) * 0.15 + 0.85;
    vec3 col = vec3(r, g, b) * scanline;
    col += vec3(0.0, 0.8, 1.0) * smoothstep(0.7, 0.0, abs(uv.x)) * (0.3 + bass * 0.5);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
