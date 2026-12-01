/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "laserFreq", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    // Perspective grid tunnel
    vec2 puv = uv;
    float persp = 1.0 / (abs(puv.y) + 0.1);
    vec2 gridCoord = vec2(puv.x * persp, persp - t * 2.0);
    vec2 grid = fract(gridCoord * gridScale) - 0.5;
    float line = smoothstep(0.4, 0.45, max(abs(grid.x), abs(grid.y)));
    
    // Laser beams
    float beams = 0.0;
    for(float i = 1.0; i < 4.0; i++) {
        float lx = sin(t * i * 0.7 + i) * 0.5;
        float beam = 0.02 / abs(uv.x - lx);
        beams += beam * sin(t * laserFreq + i);
    }
    
    // Color mixing
    vec3 baseColor = hsv2rgb(vec3(hueShift + uv.y * 0.2 + t * 0.1, 0.8, 0.9));
    vec3 col = vec3(0.0);
    
    col += (1.0 - line) * baseColor * persp * 0.3;
    col += beams * baseColor * glowIntensity;
    
    // Vignette and dark background enforcement
    col *= smoothstep(1.5, 0.2, length(uv));
    col = clamp(col, 0.0, 1.0);
    
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}