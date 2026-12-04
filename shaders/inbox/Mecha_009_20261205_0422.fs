/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float core = smoothstep(0.4, 0.38, r) + smoothstep(0.2, 0.18, r);
    float plasma = sin(r * 20.0 - t * 4.0 + sin(a * complexity) * 2.0);
    
    vec2 uv_gear = rot(t * 0.5) * uv;
    float gear = abs(sin(atan(uv_gear.y, uv_gear.x) * complexity + t)) * 0.15;
    float gearRing = smoothstep(0.8 + gear, 0.78 + gear, r) - smoothstep(0.6, 0.58, r);
    
    vec2 uv_reticle = rot(-t * 0.3) * uv;
    float reticle = step(0.9, r) * step(r, 0.95) * (step(0.7, fract(atan(uv_reticle.y, uv_reticle.x) * 4.0 / 3.14159)) );
    
    vec3 baseColor = hsv2rgb(vec3(hueShift + r * 0.2 + t * 0.05, 0.8, 1.0));
    vec3 col = vec3(0.0);
    
    col += baseColor * core * (1.0 + pulse * sin(t * 5.0));
    col += hsv2rgb(vec3(hueShift + 0.5, 0.9, 1.0)) * max(0.0, plasma) * gearRing;
    col += vec3(0.8, 0.9, 1.0) * gearRing * 0.8;
    col += vec3(0.2, 1.0, 0.6) * reticle;
    
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}