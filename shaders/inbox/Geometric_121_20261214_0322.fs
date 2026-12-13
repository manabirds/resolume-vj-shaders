/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
    
    float angle = atan(uv.y, uv.x);
    float r = length(uv);
    
    float segments = complexity;
    angle = mod(angle + t * 0.2, 6.2831853 / segments);
    angle = abs(angle - 3.14159 / segments);
    
    vec2 st = vec2(cos(angle), sin(angle)) * r;
    
    float pattern = sin(st.x * 10.0 + t) * cos(st.y * 10.0 - t);
    float mandala = smoothstep(0.0, 0.1, abs(pattern) - 0.05);
    
    float ring = sin(r * 15.0 - t * 2.0 + beat * 0.5);
    mandala += smoothstep(0.8, 1.0, abs(ring));
    
    vec3 baseColor = primaryColor.rgb;
    vec3 col = hsv2rgb(vec3(fract(r * 0.2 + hueShift + t * 0.1), 0.8, 1.0)) * (1.0 - mandala);
    col += baseColor * (1.0 - smoothstep(0.0, 0.2, r)) * (1.0 + audioMed);
    col *= glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
