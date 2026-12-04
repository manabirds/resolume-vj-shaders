/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 60.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }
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

float streamLine(vec2 uv, float t) {
    float row = floor(uv.y);
    float h = hash11(row * 13.57);
    float speedMult = mix(0.5, 2.5, h);
    float dir = (hash11(row * 3.14) > 0.5) ? 1.0 : -1.0;
    float xCoord = uv.x + t * speedMult * dir * streamSpeed;
    
    float seg = floor(xCoord * 3.0);
    float segH = hash21(vec2(row, seg));
    if (segH < 0.45) return 0.0;
    
    float edge = abs(fract(uv.y) - 0.5);
    float line = smoothstep(0.4, 0.02, edge);
    float dash = smoothstep(0.1, 0.2, fract(xCoord * 3.0)) * smoothstep(0.9, 0.8, fract(xCoord * 3.0));
    return line * dash * segH;
}

float getWavePattern(vec2 p, float t, float splitOffset) {
    vec2 uv = p;
    uv.x += splitOffset;
    
    float sliceY = floor(uv.y * sliceDensity);
    float sliceRand = hash11(sliceY + floor(t * 4.0));
    float shift = (sliceRand - 0.5) * 0.4 * glitchIntensity * step(0.65, hash11(sliceY * 7.19 + floor(t * 6.0)));
    uv.x += shift;
    
    float wave = sin(uv.y * waveFrequency + t * 2.0) * 0.2;
    float wave2 = cos(uv.y * (waveFrequency * 1.7) - t * 1.5) * 0.1;
    uv.x += wave + wave2;
    
    vec2 gridUv = vec2(uv.x * 6.0, uv.y * sliceDensity * 0.5);
    float streams = streamLine(gridUv, t);
    
    float centerWave = abs(uv.x);
    float beam = 0.015 / (centerWave * centerWave + 0.015);
    float pulse = 0.6 + 0.4 * sin(uv.y * 8.0 - t * 4.0);
    
    return streams * 1.2 + beam * pulse * 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    float r = getWavePattern(uv, t, chromaSplit);
    float g = getWavePattern(uv, t, 0.0);
    float b = getWavePattern(uv, t, -chromaSplit);
    
    vec3 baseCol = vec3(r, g, b);
    vec3 neonHue = hsv2rgb(vec3(fract(hueShift + uv.y * 0.2 + t * 0.05), 0.85, 1.0));
    
    vec3 col = baseCol * neonHue * (1.0 + glowIntensity);
    col += vec3(pow(g, 3.0)) * 0.6; // High-contrast core specular
    
    // Contrast compression and black clipping
    col = max(col - 0.04, vec3(0.0));
    col = col / (1.0 + col * 0.4);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}