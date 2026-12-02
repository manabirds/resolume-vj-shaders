/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "beamDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 1.5;
    
    vec3 col = vec3(0.0);
    
    // Safe center, volumetric laser fan
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    for (float i = 1.0; i <= 6.0; i++) {
        float fi = i;
        float beamAngle = t * (0.2 + fi * 0.1) + fi * 1.047;
        float dist = abs(mod(a - beamAngle + 3.1415, 6.2831) - 3.1415);
        
        float beam = smoothstep(0.15 / beamDensity, 0.0, dist);
        beam *= smoothstep(1.5, 0.1, r);
        
        vec3 laserCol = hsv2rgb(vec3(fract(hueShift + fi * 0.15 + t * 0.05), 0.9, 1.0));
        col += beam * laserCol * glowIntensity;
    }
    
    // High-speed perspective grid at bottom
    if (uv.y < 0.0) {
        vec2 p = uv;
        p.y = 1.0 / (abs(p.y) + 0.05);
        p.x *= p.y * gridScale;
        p.y += t * 2.0;
        
        vec2 grid = fract(p) - 0.5;
        float line = smoothstep(0.1, 0.0, abs(grid.x)) + smoothstep(0.1, 0.0, abs(grid.y));
        line *= clamp(uv.y * -4.0, 0.0, 1.0);
        
        vec3 gridCol = hsv2rgb(vec3(fract(hueShift + 0.6), 0.8, 1.0));
        col += line * gridCol * glowIntensity * 0.8;
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}