/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An orbiting exterior sci-fi reactor assembly of interlocking epicyclic gears and shielded energy coils spins sharply in pitch-black space under sweeping metallic rim illumination.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float gearAngle = a * 12.0 + t * 2.0;
    float gear = smoothstep(0.6, 0.65, sin(gearAngle)) * 0.3;
    
    float ring1 = abs(r - (1.2 + bass * 0.15 + gear));
    float glow1 = 0.03 / (ring1 + 0.01);
    
    float bladeAngle = a * 6.0 - t * 3.0;
    float turbine = smoothstep(0.2, 0.8, abs(sin(bladeAngle))) * step(r, 1.0) * step(0.3, r);
    
    float core = 0.08 / (r + 0.02 + bass * 0.1);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * glow1 * uMetallic;
    col += vec3(1.0, 0.3, 0.9) * turbine * 0.8;
    col += vec3(0.9, 0.95, 1.0) * core * 1.5;
    
    col = col / (1.0 + col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
