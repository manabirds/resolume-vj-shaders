/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-Fi Mecha & Reactor Core overlay with metallic bevels and glowing plasma rings.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    uv *= scale;
    
    float t = mod(TIME * speed * 0.5, 6.2831853);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float audioP = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.4;
    
    // Outer Reticle & Laser Lock
    float reticle = abs(r - 0.75) * 40.0;
    reticle = smoothstep(0.8, 1.0, 1.0 - clamp(reticle, 0.0, 1.0));
    
    // Toothed Gears
    vec2 guv = rot(t) * uv;
    float gearAngle = atan(guv.y, guv.x);
    float teeth = sin(gearAngle * gearTeeth) * 0.15 + 0.85;
    float gear = smoothstep(0.42, 0.44, r / teeth) - smoothstep(0.48, 0.5, r / teeth);
    
    // Inner Plasma Rings
    vec2 puv = rot(-t * 1.5) * uv;
    float plasmaAngle = atan(puv.y, puv.x);
    float plasmaRing = smoothstep(0.25, 0.28, r) - smoothstep(0.32, 0.35, r);
    plasmaRing *= (sin(plasmaAngle * 16.0 + t * 4.0) * 0.5 + 0.5);
    
    // Center Core Energy
    float core = smoothstep(0.18 + audioP, 0.0, r);
    
    vec3 colBase = hsv2rgb(vec3(fract(0.55 + hueShift + r * 0.2), 0.8, 1.0));
    vec3 col = vec3(0.0);
    
    col += colBase * gear * 1.2;
    col += vec3(0.0, 0.9, 1.0) * plasmaRing * 1.5;
    col += vec3(1.0, 0.3, 0.1) * reticle * 0.8;
    col += vec3(0.8, 0.95, 1.0) * core * (2.0 + audioP);
    
    col *= glowIntensity;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
