/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + twist * r;
    
    vec2 p = vec2(cos(a), sin(a)) * r * density;
    p += tCircle * 1.5;
    
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p.x += 0.3 / fi * sin(fi * 3.0 * p.y + tCircle.x * 2.0);
        p.y += 0.3 / fi * cos(fi * 3.0 * p.x + tCircle.y * 2.0);
    }
    
    float v1 = length(p);
    float v2 = sin(p.x + p.y + tCircle.x);
    
    float colHue = fract(v1 * 0.1 + v2 * 0.15 + hueShift + phase * 0.1);
    vec3 col = hsv2rgb(vec3(colHue, saturation, 0.9));
    
    float pulse = 0.5 + 0.5 * cos(phase * 6.2831853);
    col += vec3(glow * 0.4) * (0.5 + 0.5 * sin(v2 * 4.0)) * (1.0 + audioMed * 0.5 + pulse * 0.2);
    
    gl_FragColor = vec4(col, 1.0);
}
