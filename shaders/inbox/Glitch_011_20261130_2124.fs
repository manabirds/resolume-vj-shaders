/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Controlled digital glitch blocks and CRT scanlines for Layer 3 overlay.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockSize", "TYPE": "float", "DEFAULT": 15.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scanlineDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 }
  ]
}*/

#ifdef GL_ES
precision mediump float;
#endif

float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.5;
    
    // Block noise coordinates
    vec2 blockSt = floor(st * blockSize);
    float r = random(blockSt + floor(t * 8.0));
    
    // Mask for center framing
    float dist = length(st);
    float centerMask = smoothstep(0.7, 0.1, dist);
    
    // Digital glitch stream triggers
    float lineTrigger = step(0.92 - glitchIntensity * 0.15, random(vec2(blockSt.y, floor(t * 12.0))));
    float blockTrigger = step(0.85, r) * lineTrigger;
    
    // Base digital graphics (rings and grid streams)
    float grid = step(0.95, fract(st.x * blockSize + t)) + step(0.95, fract(st.y * blockSize - t));
    float shape = smoothstep(0.02, 0.0, abs(sin(dist * 20.0 - t * 4.0) - 0.5)) * 0.5;
    shape += blockTrigger * 0.8 + grid * 0.3;
    
    // Apply chromatic aberration bars
    float ca = chromaticAberration * 0.02 * (lineTrigger + 0.1);
    vec3 col;
    col.r = shape + step(0.9, random(blockSt + vec2(ca, 0.0))) * blockTrigger;
    col.g = shape;
    col.b = shape + step(0.9, random(blockSt - vec2(ca, 0.0))) * blockTrigger;
    
    // Hue shift and coloring
    vec3 hsv = vec3(fract(hueShift + dist * 0.5 + r * 0.2), 0.75, col.g);
    col = mix(col, hsv2rgb(hsv), 0.6);
    
    // CRT Scanline interference
    float scanline = sin(gl_FragCoord.y * scanlineDensity * 1.5) * 0.15 + 0.85;
    col *= scanline;
    
    // Apply framing and glow
    col *= centerMask * glowIntensity;
    
    // Strict negative space anti-whiteout
    col = clamp(col, 0.0, 1.0);
    col = pow(col, vec3(1.2)); // Soft highlight compression
    
    // Layer 3 alpha blending requirement (Alpha = Luma)
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, luma);
}