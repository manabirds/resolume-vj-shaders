/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "laserInt", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.3333, 0.6666, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 1.5;
    
    vec3 col = vec3(0.0);
    
    // Perspective grid tunnel
    vec2 puv = uv;
    float persp = 1.0 / (abs(puv.y) + 0.1);
    puv.x *= persp;
    puv.y = persp - t;
    
    vec2 grid = fract(puv * gridScale);
    vec2 gridSmooth = fwidth(puv * gridScale);
    vec2 gridLine = smoothstep(0.05 + gridSmooth, 0.05, abs(grid - 0.5));
    
    float gridPattern = max(gridLine.x, gridLine.y) * step(0.0, uv.y);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + 0.55 + persp * 0.05, 0.9, 0.9));
    col += baseCol * gridPattern * persp * 0.3 * glowIntensity;
    
    // Horizon glow
    float horizon = 1.0 / (abs(uv.y) + 0.02);
    col += hsv2rgb(vec3(hueShift + 0.1, 0.8, 1.0)) * horizon * 0.05 * glowIntensity;
    
    // Volumetric concert lasers
    for(float i = 0.0; i < 4.0; i++) {
        float angle = t * 0.5 + i * 1.57;
        vec2 laserPos = vec2(cos(angle), sin(angle * 0.7)) * 0.5;
        float d = length(uv - laserPos);
        float beam = 0.01 / (d + 0.01);
        vec3 laserCol = hsv2rgb(vec3(hueShift + i * 0.25, 0.8, 1.0));
        col += laserCol * beam * laserInt * 0.4;
    }
    
    // Vignette and contrast
    col *= smoothstep(1.5, 0.2, length(uv));
    col = clamp(col, 0.0, 1.0);
    
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}