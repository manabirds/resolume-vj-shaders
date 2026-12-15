/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.9, 0.1, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    for(float i = 1.0; i < 4.0; i++) {
        p.x += sin(p.y * twist + tCircle.x + i) * 0.5;
        p.y += cos(p.x * twist + tCircle.y + i) * 0.5;
    }
    
    float pattern = sin(p.x + p.y) * 0.5 + 0.5;
    float plasma = sin(length(p) * 2.0 - t + audioMed * 0.5) * 0.5 + 0.5;
    
    vec3 baseHue = hsv2rgb(vec3(fract(hueShift + pattern * 0.4 + t * 0.1), 0.85, 0.9));
    vec3 col = mix(baseHue, primaryColor.rgb, plasma);
    
    col *= (0.6 + 0.4 * sin(pattern * 6.2831853));
    col += pow(plasma, 3.0) * glowIntensity * primaryColor.rgb;
    
    gl_FragColor = vec4(col, 1.0);
}
