/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * swirlDensity;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y * fi + tCircle.x + fi), cos(p.x * fi + tCircle.y - fi)) * (warpIntensity / fi);
    }
    
    float v = sin(p.x + p.y) * 0.5 + 0.5;
    float b = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass * 0.3;
    
    float hue = fract(v * 0.6 + t * 0.159 + hueShift + b);
    vec3 col = hsv2rgb(vec3(hue, colorSaturation, brightness));
    col += vec3(sin(p.x), cos(p.y), sin(p.x + p.y)) * 0.2;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
