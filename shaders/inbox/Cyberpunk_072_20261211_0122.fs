/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gateSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.8, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0);

    vec3 col = vec3(0.0);
    
    // Perspective 3D Neon Tunnel setup
    vec2 p = uv;
    float d = length(p);
    
    // Prevent division by zero and center distortion
    if (d < 0.001) d = 0.001;
    
    vec2 uvTunnel = vec2(p.x / d, 1.0 / d + t * gateSpeed);
    
    // Hexagonal gate repetition
    uvTunnel.y = mod(uvTunnel.y, 2.0);
    float gateShape = max(abs(p.x), abs(p.y) * 0.866 + abs(p.x) * 0.5);
    
    // Neon wireframe beam lines
    float lines = smoothstep(0.02, 0.0, abs(fract(gateShape * 5.0 - t * 2.0) - 0.5) - 0.1);
    
    vec3 glowColor = mix(neonColor.rgb, vec3(0.0, 0.9, 1.0), sin(t + d * 2.0) * 0.5 + 0.5);
    col += glowColor * lines * (d * bloomPower + audioBass * 1.5);
    
    // Symmetrical concert laser fans
    float angle = atan(p.y, p.x);
    float lasers = pow(abs(sin(angle * 6.0 + t)), 16.0);
    col += vec3(1.0, 0.2, 0.5) * lasers * laserIntensity * (0.5 + audioHigh);

    // Central deep void & floor reflection simulation
    col *= smoothstep(0.0, 0.15, d);
    col += glowColor * (0.1 / (d + 0.1)) * (0.5 + beatPulse * 0.5);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
