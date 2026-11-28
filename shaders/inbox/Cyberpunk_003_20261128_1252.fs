/*{
  "DESCRIPTION": "Cyberpunk Neon HUD Hologram Ring Scanner for Layer 3 Overlay",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "hudScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glitchPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobeRate", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    st *= hudScale;
    
    float t = TIME * speed;
    float r = length(st);
    float a = atan(st.y, st.x);
    
    a += t * rotationSpeed;
    
    float ringWave = sin(r * ringDensity * 12.0 - t * 4.0);
    float rings = smoothstep(0.85, 0.98, ringWave) * smoothstep(0.8, 0.2, r);
    
    float ticks = smoothstep(0.95, 0.99, sin(a * 24.0 + sin(t * 2.0) * glitchPulse * 4.0));
    ticks *= smoothstep(0.1, 0.45, r) * smoothstep(0.5, 0.4, r);
    
    float cross = (smoothstep(0.003, 0.0, abs(st.x)) + smoothstep(0.003, 0.0, abs(st.y))) * smoothstep(0.35, 0.05, r);
    
    float sweep = smoothstep(0.0, 0.5, sin(a - t * 3.0)) * smoothstep(0.6, 0.0, r);
    
    float mask = (rings * 0.8 + ticks * 0.7 + cross * 1.0 + sweep * 0.4) * laserIntensity;
    
    if (strobeRate > 0.01) {
        float strobe = step(0.5, sin(TIME * strobeRate * 40.0));
        mask *= strobe;
    }
    
    float baseHue = fract(0.55 + hueShift + r * 0.2 + a * 0.05);
    vec3 color = hsv2rgb(vec3(baseHue, 0.85, mask));
    
    color += vec3(0.0, 0.8, 1.0) * (0.015 / (r + 0.05)) * laserIntensity * 0.3;
    
    float luma = clamp(dot(color, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    
    gl_FragColor = vec4(color, luma);
}