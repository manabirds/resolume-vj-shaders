/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic cyber data streams with chromatic aberration and slice glitches.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaAmount", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 12.0, "MIN": 1.0, "MAX": 30.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "waveDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 2.0, "MAX": 40.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float n = i.x + i.y * 57.0;
    return mix(mix(hash(n + 0.0), hash(n + 1.0), f.x),
               mix(hash(n + 57.0), hash(n + 58.0), f.x), f.y);
}

float channelVisual(vec2 uv, float t) {
    // Slice Displacement
    float sliceId = floor(uv.y * sliceFrequency);
    float sliceNoise = noise(vec2(sliceId, floor(t * 8.0)));
    if (sliceNoise > 0.6) {
        uv.x += (sliceNoise - 0.6) * sliceDisplacement;
    }
    
    // Fast scrolling data stream
    float stream = sin(uv.x * waveDensity + t * 10.0 + sin(uv.y * 5.0 + t * 2.0) * 3.0);
    stream = smoothstep(0.2, 0.9, stream);
    
    // Fine grid data lines
    float grid = step(0.92, fract(uv.y * 40.0)) * step(0.3, noise(vec2(uv.x * 10.0, t * 5.0)));
    
    // Horizontal digital bars
    float bar = smoothstep(0.4, 0.0, abs(sin(uv.y * 3.0 + t * 3.0) - uv.x));
    
    return clamp(stream * 0.6 + grid * 0.8 + bar * 0.5, 0.0, 1.0);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = TIME * speed;
    
    // RGB Split Channels
    vec2 shift = vec2(chromaAmount, 0.0);
    float r = channelVisual(uv + shift, t);
    float g = channelVisual(uv, t);
    float b = channelVisual(uv - shift, t);
    
    vec3 col = vec3(r, g, b);
    
    // Colorize and Shift Hue
    vec3 baseColor = hsv2rgb(vec3(hueShift + uv.x * 0.3 + t * 0.1, 0.8, 1.0));
    col *= baseColor;
    
    // Apply Glow and Compression
    col *= glowIntensity;
    col = col / (1.0 + col * 0.5); // Soft highlight compression
    
    // Ensure deep dark background
    col = clamp(col - vec3(0.03), 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}