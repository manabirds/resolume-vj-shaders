/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 }, { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= rot(tCircle.x * 0.2);
    
    vec3 col = vec3(0.0);
    float zDist = 0.5 / (abs(uv.y) + 0.05);
    
    vec2 p = uv * zDist;
    float d = max(abs(p.x), abs(p.y));
    
    float zOffset = TIME * speed * 2.0 + audioBass * 0.5;
    float zLayer = fract(d * 0.5 - zOffset * 0.2);
    
    float gate = smoothstep(0.4, 0.45, abs(fract(d * tunnelDensity - zOffset) - 0.5));
    float mask = smoothstep(0.0, 0.1, d) * smoothstep(10.0, 2.0, d);
    
    vec3 neonColor = mix(primaryColor.rgb, secondaryColor.rgb, sin(d + t) * 0.5 + 0.5);
    
    float glow = (1.0 - gate) * glowIntensity * (1.0 + audioVolume);
    col += neonColor * glow * mask * (1.0 / (d * 0.5 + 0.1));
    
    float rayFan = abs(atan(uv.y, uv.x));
    float rays = pow(sin(rayFan * 8.0 + t * 2.0) * 0.5 + 0.5, 4.0);
    col += primaryColor.rgb * rays * 0.3 * mask;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
