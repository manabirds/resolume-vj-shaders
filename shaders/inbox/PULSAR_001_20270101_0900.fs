/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A tilted high-energy neutron star sweeps twin collimated lighthouse jets while launching razor equatorial compression rings across sparse pitch-black space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = shapeAudio(uAudioLow) * 0.6;
    
    // Tilted precession transform
    float tilt = 0.35;
    vec2 p = vec2(uv.x * cos(tilt) - uv.y * sin(tilt), uv.x * sin(tilt) + uv.y * cos(tilt));
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    float rot = TIME * uSpeed;
    
    // Outward-propagating relativistic equatorial rings
    float ringPhase = r * uRingFreq - rot * 3.0;
    float rings = pow(max(sin(ringPhase), 0.0), 8.0) * exp(-r * 2.2);
    vec3 ringCol = vec3(0.0, 0.75, 1.0) * rings * (1.2 + kick * 2.0);
    
    // Collimated synchrotron lighthouse beams
    float beamAngle = (theta - rot) * uBeamCount;
    float beams = pow(abs(cos(beamAngle)), uBeamTightness) * exp(-r * 1.2);
    vec3 beamCol = vec3(0.4, 0.85, 1.0) * beams * 2.2;
    
    // Star core reciprocal glow with kick blowout protection
    float coreGlow = (0.015 / (r + 0.005)) * (1.0 + kick * 2.5);
    vec3 coreCol = mix(vec3(0.1, 0.5, 1.0), vec3(1.0), clamp(coreGlow - 0.5, 0.0, 1.0)) * coreGlow;
    
    vec3 col = ringCol + beamCol + coreCol;
    
    // ACES tonemapping to compress intense center spikes
    col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
