/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Energetic RGB split cyber data waves and slice displacement",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 50.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 5.0, "MAX": 60.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "waveDistort", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float dataStream(vec2 uv, float t) {
    float sliceId = floor(uv.y * sliceFrequency);
    float randShift = (hash(vec2(sliceId, floor(t * 4.0))) - 0.5) * waveDistort * 0.4;
    float sineWave = sin(uv.y * 8.0 + t * 3.0) * waveDistort * 0.08;
    uv.x += randShift + sineWave;
    
    vec2 grid = vec2(floor(uv.x * streamDensity), sliceId);
    float cellRand = hash(grid);
    float activeBar = step(0.65, cellRand);
    
    float scroll = fract(uv.x * streamDensity - t * (1.5 + cellRand * 3.0));
    float beam = smoothstep(0.0, 0.15, scroll) * smoothstep(1.0, 0.6, scroll);
    
    float lineV = abs(fract(uv.y * sliceFrequency) - 0.5);
    float core = smoothstep(0.4, 0.05, lineV);
    
    return activeBar * beam * core;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    float split = chromaSplit * (0.8 + 0.4 * sin(t * 4.0));
    
    // RGB Chromatic Aberration sampling
    float r = dataStream(uv + vec2(split, 0.0), t);
    float g = dataStream(uv, t * 1.03);
    float b = dataStream(uv - vec2(split, 0.0), t * 0.97);

    // Fine energy pulse waveform in center
    float centerWave = exp(-18.0 * uv.y * uv.y);
    float waveLine = smoothstep(0.03, 0.0, abs(uv.y - sin(uv.x * 12.0 + t * 5.0) * 0.06 * waveDistort));
    r += waveLine * centerWave * 1.2;
    b += waveLine * centerWave * 1.4;

    vec3 col = vec3(r, g, b);
    
    // Neon coloring & hue rotation
    vec3 baseColorR = hsv2rgb(vec3(fract(0.95 + hueShift), 0.85, 1.0));
    vec3 baseColorG = hsv2rgb(vec3(fract(0.48 + hueShift), 0.9, 1.0));
    vec3 baseColorB = hsv2rgb(vec3(fract(0.62 + hueShift), 0.85, 1.0));
    
    vec3 finalCol = col.r * baseColorR + col.g * baseColorG + col.b * baseColorB;
    
    // Glow compression & Strobe modulation
    finalCol *= glowIntensity;
    float flash = 1.0 + strobe * sin(TIME * 30.0) * 0.3;
    finalCol *= max(flash, 0.0);
    finalCol = finalCol / (1.0 + finalCol * 0.3); // Tone compression
    
    // Layer 3 Add/Screen safe Alpha
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}