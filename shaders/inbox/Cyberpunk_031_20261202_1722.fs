/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "laserFreq", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "warp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 1.5;
    
    vec2 p = uv;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    vec3 col = vec3(0.0);
    
    float invZ = 1.0 / (abs(p.y) + 0.05);
    vec2 gridCoord = vec2(p.x * invZ, invZ - t);
    vec2 cell = fract(gridCoord * gridScale);
    float gridLine = step(0.85, max(cell.x, cell.y));
    
    float horizon = step(0.0, p.y);
    
    if (p.y < 0.0) {
        float d = abs(p.y);
        float f = clamp(1.0 - d * 2.0, 0.0, 1.0);
        vec3 baseCol = hsv2rgb(vec3(hueShift + t * 0.05 + invZ * 0.01, 0.8, 0.9));
        col += baseCol * gridLine * f * glowIntensity * 1.2;
    }
    
    float lasers = sin(a * laserFreq + t * 3.0) * 0.5 + 0.5;
    lasers = pow(lasers, 4.0) * smoothstep(0.1, 0.8, r);
    vec3 laserCol = hsv2rgb(vec3(hueShift + 0.5 + r * 0.2, 0.9, 1.0));
    col += laserCol * lasers * glowIntensity;
    
    float centerGlow = 0.05 / (r + 0.1);
    col += hsv2rgb(vec3(hueShift, 0.5, 1.0)) * centerGlow * 0.5;
    
    col = clamp(col, 0.0, 1.0);
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}