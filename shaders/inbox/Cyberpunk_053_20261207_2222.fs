/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/

vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main(void) {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.5 + phase * 2.0;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse;
    float audioBoost = 1.0 + audioBass * 0.5;
    
    vec2 p = uv;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    // Empty center safety
    if (r < 0.05) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    // Tunnel effect
    float numGates = density;
    float z = fract(t - 1.0 / (r + 0.1));
    
    // Hexagon / Triangle tunnel shape
    float n = 6.0;
    float d = cos(floor(0.5 + a * n / 6.2831853) * 6.2831853 / n - a) * r;
    
    float pattern = smoothstep(0.4, 0.45, abs(fract(d * numGates + t * 2.0) - 0.5));
    
    vec3 col = vec3(0.0);
    float intensity = (1.0 / (r * r + 0.1)) * (0.5 + 0.5 * beat) * audioBoost;
    
    vec3 baseCol = primaryColor.rgb;
    vec3 colShift = palette(hueShift + z + r, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0,0.33,0.67));
    
    col = mix(baseCol, colShift, 0.5) * pattern * intensity * glow;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}