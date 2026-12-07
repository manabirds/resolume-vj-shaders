/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Chromatic Cyber Data-Stream Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "sliceGlitch", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAudio", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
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

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float streamPattern(vec2 uv, float t) {
    // Horizontal slices glitch displacement
    float sliceBlock = floor(uv.y * 24.0);
    float sliceRnd = hash11(sliceBlock + floor(t * 8.0));
    if (sliceRnd > 0.65) {
        uv.x += (hash11(sliceBlock * 1.7) - 0.5) * sliceGlitch * 0.4;
    }
    
    // Vertical fast scrolling lines
    float colId = floor(uv.x * streamDensity);
    float colFrac = fract(uv.x * streamDensity) - 0.5;
    float colRnd = hash11(colId * 7.13);
    
    // Speed variation per column
    float vSpeed = (0.5 + colRnd * 1.5) * speed;
    float yCoord = uv.y + t * vSpeed * 1.5;
    
    // Segment packets
    float seg = fract(yCoord * 3.0 + colRnd * 5.0);
    float packet = smoothstep(0.0, 0.1, seg) * (1.0 - smoothstep(0.4, 0.8, seg));
    
    // Core beam sharpness
    float beam = exp(-abs(colFrac) * 12.0) * packet;
    
    // Cyber horizontal grid scan accents
    float hScan = sin(uv.y * 120.0 + t * 6.0);
    hScan = smoothstep(0.7, 0.98, hScan) * 0.4;
    
    // Center accentuating lens
    float centerMask = smoothstep(1.3, 0.1, length(uv * vec2(0.8, 1.2)));
    
    return (beam + beam * hScan * 2.0) * centerMask;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    // Beat & audio modulation
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioFactor = (audioBass * 0.8 + audioMed * 0.4) * pulseAudio;
    float glitchBoost = 1.0 + beatPulse * 0.4 + audioFactor * 0.6;
    
    // Chromatic separation vectors
    float split = chromaSplit * glitchBoost * (1.0 + 0.5 * sin(t * 4.0));
    vec2 dir = normalize(uv + vec2(0.001));
    
    // Sampling separated RGB channels
    float r = streamPattern(uv + dir * split, t);
    float g = streamPattern(uv, t * 1.02);
    float b = streamPattern(uv - dir * split, t * 1.04);
    
    vec3 col = vec3(r, g, b);
    
    // Tint with primary color & hueShift
    vec3 baseColor = laserColor.rgb;
    baseColor = hsv2rgb(vec3(fract(hueShift + t * 0.05), 0.85, 1.0));
    col = mix(col, col * baseColor * 2.2, 0.65);
    
    // Specular glow and highlight compression
    col *= glowIntensity * (1.1 + beatPulse * 0.3);
    col += vec3(pow(g, 3.0) * 0.6);
    col = col / (1.0 + col * 0.35); // Soft tonemap, black remains 0.0
    
    // Layer 3 overlay alpha calculation (Max RGB channel)
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}