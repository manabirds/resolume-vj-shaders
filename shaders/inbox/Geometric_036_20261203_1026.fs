/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel for Layer 3 Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    st *= zoom;
    
    float t = TIME * speed * 0.5;
    float r = length(st);
    float a = atan(st.y, st.x) + t * 0.2;
    
    // Kaleidoscope polar mapping
    float N = floor(sides);
    float sector = 2.0 * PI / N;
    a = mod(a, sector) - sector * 0.5;
    a = abs(a);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    // Infinite tunnel geometric rings
    float logR = log(r + 0.001) * ringDensity - t;
    float gridLines = abs(sin(logR * 6.0));
    gridLines = smoothstep(0.85, 0.98, gridLines);
    
    // Sacred geometric cross patterns
    float geoPattern = abs(sin(p.x * 20.0 + t) * cos(p.y * 20.0 - t));
    geoPattern = smoothstep(0.6, 0.95, geoPattern);
    
    // Star lattice inside geometry
    float star = abs(sin(a * N + logR * 3.0));
    star = pow(star, 8.0);
    
    float finalShape = gridLines * 0.6 + geoPattern * 0.5 + star * 0.8;
    
    // Distance field mask to keep center transparent for layer safety
    float centerMask = smoothstep(0.08, 0.25, r);
    finalShape *= centerMask;
    
    // Color generation
    float hue = fract(hueShift + logR * 0.15 + a / (2.0 * PI));
    vec3 baseCol = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    // Strobe frequency
    float strobeFreq = mix(1.0, step(0.5, sin(TIME * 40.0)), strobe);
    
    vec3 finalCol = baseCol * finalShape * glowIntensity * strobeFreq;
    
    // Highlight compression to avoid whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.3);
    
    // Layer 3 Additive Alpha blend safety
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}