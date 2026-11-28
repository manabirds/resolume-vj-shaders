/*{
  "DESCRIPTION": "Cyberpunk Hologram Laser Grid & HUD Scanner",
  "CREDIT": "VJ Visuals",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "laserBeam", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "warp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    float horizon = abs(st.y) + 0.05;
    vec2 p = vec2(st.x / horizon, 1.0 / horizon);
    p.x *= (1.0 + warp * horizon);
    vec2 gridUV = fract(p * (gridDensity * 0.1) + vec2(0.0, t * 1.5)) - 0.5;
    float gridLine = smoothstep(0.45, 0.5, max(abs(gridUV.x), abs(gridUV.y))) * horizon * 1.5;

    float r = length(st) / (ringScale * 0.5);
    float angle = atan(st.y, st.x);
    float ring1 = abs(sin(r * 20.0 - t * 3.0));
    float ringDash = step(0.2, sin(angle * 12.0 + t * 2.0));
    float rings = smoothstep(0.92, 0.98, ring1) * ringDash * smoothstep(1.5, 0.2, r);

    float beam1 = smoothstep(0.02, 0.0, abs(st.y - sin(t * 1.5) * 0.35)) * laserBeam;
    float rays = pow(max(0.0, sin(angle * 8.0 - t * 4.0)), 8.0) * smoothstep(0.8, 0.1, r);

    float cyanLum = gridLine * 0.8 + rings * 1.5 + rays * 0.6;
    float magentaLum = beam1 * 1.2 + rings * 0.5;

    vec3 colorCyan = hsv2rgb(vec3(0.5 + hueShift, 0.85, 1.0));
    vec3 colorMagenta = hsv2rgb(vec3(0.85 + hueShift, 0.9, 1.0));

    vec3 finalCol = (colorCyan * cyanLum + colorMagenta * magentaLum) * glowPower;
    finalCol += colorCyan * (0.15 / (horizon + 0.2));

    float luma = clamp(dot(finalCol, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(finalCol, luma);
}