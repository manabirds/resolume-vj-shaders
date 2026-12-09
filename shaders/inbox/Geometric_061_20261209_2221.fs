/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed + phase * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    a += sin(r * twist - t) * 0.5;
    float segments = density;
    float ma = mod(a, 6.2831853 / segments) - (3.14159265 / segments);
    vec2 muv = vec2(cos(ma), sin(ma)) * r;
    
    float d = abs(muv.x * scale - 0.3) + abs(muv.y * scale);
    float pattern = smoothstep(0.15, 0.02, d);
    
    float pulse = 0.5 + 0.5 * sin(t * 2.0 + audioBass * 2.0);
    pattern *= (1.0 + audioMed * 1.5);
    
    vec3 baseCol = primaryColor.rgb;
    vec3 col = baseCol * pattern * glow * (1.0 + pulse * 0.3);
    
    float ring = abs(sin(r * 10.0 - t * 2.0));
    col += baseCol * smoothstep(0.9, 0.95, ring) * 0.5 * (1.0 + audioHigh);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}