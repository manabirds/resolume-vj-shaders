/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed + phase * 2.0;
    float b = 0.5 + 0.5 * cos(phase * 6.2831853);
    float audioBoost = 1.0 + audioBass * pulse * 0.8;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float id = floor(r * density - t);
    float z = fract(r * density - t);
    
    float hex = max(abs(uv.x), abs(uv.x * 0.5 + uv.y * 0.866025));
    hex = max(hex, abs(uv.x * 0.5 - uv.y * 0.866025));
    
    float ring = smoothstep(0.4, 0.45, hex) - smoothstep(0.45, 0.5, hex);
    
    float beam = ring * (1.0 / (z + 0.1)) * audioBoost;
    
    vec3 colBase = primaryColor.rgb;
    vec3 colAlt = hsv2rgb(vec3(hueShift + 0.8, 0.9, 1.0));
    vec3 col = mix(colBase, colAlt, mod(id, 2.0)) * beam * glow;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}