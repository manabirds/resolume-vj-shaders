/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "vortex", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159265 / 4.0);
    
    vec2 p = uv * scale;
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    float audioMod = 1.0 + audioMed * 0.6;
    
    for(float i = 1.0; i < 4.0; i++) {
        p.x += sin(p.y + t * i + theta * vortex) / (i + audioMod);
        p.y += cos(p.x - t * i - r * complexity) / (i + audioMod);
    }
    
    float wave1 = sin(p.x + p.y + t);
    float wave2 = cos(r * complexity - t * 2.0);
    float intensity = abs(wave1 * wave2);
    intensity = pow(intensity, 1.5) * glow * audioMod;
    
    float colHue = hueShift + r * 0.2 + sin(t) * 0.1;
    vec3 col = hsv2rgb(vec3(colHue, 0.9, intensity));
    col += accentColor.rgb * intensity * 0.5;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
