/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "SUMMARY": "Op-Art kinetic moire interference pattern background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 25.0, "MIN": 5.0, "MAX": 60.0 },
    { "NAME": "moireDistort", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec2 center1 = vec2(cos(t * 0.7) * 0.15, sin(t * 0.5) * 0.15);
    vec2 center2 = vec2(sin(t * 0.6) * -0.15, cos(t * 0.8) * -0.15);
    
    vec2 p1 = rotate2D(t * rotationSpeed) * (st - center1);
    vec2 p2 = rotate2D(-t * rotationSpeed * 0.8) * (st - center2);
    
    float r1 = length(p1) + sin(atan(p1.y, p1.x) * 4.0 + t) * 0.05 * moireDistort;
    float r2 = length(p2) + cos(atan(p2.y, p2.x) * 6.0 - t * 1.2) * 0.05 * moireDistort;
    
    float wave1 = sin(r1 * ringDensity - t * 2.0);
    float wave2 = sin(r2 * ringDensity * 1.1 + t * 1.5);
    
    float pattern = wave1 * wave2 + sin((st.x + st.y) * ringDensity * 0.5 + t);
    pattern = mix(pattern, pattern * (1.0 + sin(t * 3.0) * pulseIntensity), 0.5);
    
    float v = clamp((pattern * 0.5 + 0.5 - 0.5) * contrast + 0.5, 0.0, 1.0);
    
    float hue = fract(hueShift + length(st) * 0.3 + v * 0.2 + t * 0.05);
    vec3 col = hsv2rgb(vec3(hue, 0.75, v));
    
    float vig = 1.0 - smoothstep(0.4, 0.85, length(st));
    col *= mix(0.75, 1.0, vig);

    gl_FragColor = vec4(col, 1.0);
}