/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159265 / 4.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * rotationSpeed;
    
    float audioBoost = 1.0 + audioBass * 0.5;
    
    // Infinite tunnel effect
    float z = 1.0 / (r + 0.05) + t;
    z = mod(z, 10.0);
    
    float pattern = 0.0;
    float ang = a * complexity;
    pattern += sin(ang + z) * 0.5 + 0.5;
    pattern += cos(ang * 2.0 - z * 1.5) * 0.5;
    
    float mandala = sin(r * scale * 10.0 - t * 2.0 + pattern);
    mandala = abs(mandala);
    mandala = pow(1.0 - mandala, 3.0);
    
    float edge = smoothstep(0.0, 0.5, r);
    float light = (mandala / (r * 2.0 + 0.2)) * glow * audioBoost;
    
    float baseHue = hueShift + z * 0.05;
    vec3 col = hsv2rgb(vec3(baseHue, 0.8, light));
    col *= primaryColor.rgb * 1.5;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
